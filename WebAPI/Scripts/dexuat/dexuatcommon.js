function initExcel(idTarget, data, columns) {
    return jexcel(document.getElementById(idTarget), {
        data: data,
        columnSorting: false,
        columns: columns,
        allowManualInsertColumn: false,
        //minDimensions: [10, 20],
        defaultColWidth: 100,
        tableOverflow: true,
        tableWidth: $('.box-noi-dung').eq(0).width() + 'px',
        contextMenu: function (obj, x, y, e) {
            var items = [];

            if (y == null) {
                // Insert a new column
                if (obj.options.allowInsertColumn == true) {
                    items.push({
                        title: 'Thêm công việc phía trên',
                        onclick: function () {
                            obj.insertColumn(1, parseInt(x), 1);
                        }
                    });
                }

                if (obj.options.allowInsertColumn == true) {
                    items.push({
                        title: 'Thêm công việc phía dưới',
                        onclick: function () {
                            obj.insertColumn(1, parseInt(x), 0);
                        }
                    });
                }

                // Delete a column
                if (obj.options.allowDeleteColumn == true) {
                    items.push({
                        title: 'Xóa công việc',
                        onclick: function () {
                            obj.deleteColumn(obj.getSelectedColumns().length ? undefined : parseInt(x));
                        }
                    });
                }

                // Rename column
                if (obj.options.allowRenameColumn == true) {
                    items.push({
                        title: obj.options.text.renameThisColumn,
                        onclick: function () {
                            obj.setHeader(x);
                        }
                    });
                }

                // Sorting
                if (obj.options.columnSorting == true) {
                    // Line
                    items.push({ type: 'line' });

                    items.push({
                        title: obj.options.text.orderAscending,
                        onclick: function () {
                            obj.orderBy(x, 0);
                        }
                    });
                    items.push({
                        title: obj.options.text.orderDescending,
                        onclick: function () {
                            obj.orderBy(x, 1);
                        }
                    });
                }
            } else {
                // Insert new row
                if (obj.options.allowInsertRow == true) {
                    items.push({
                        title: 'Thêm công việc phía trên',
                        onclick: function () {
                            obj.insertRow(1, parseInt(y), 1);
                        }
                    });

                    items.push({
                        title: 'Thêm công việc phía dưới',
                        onclick: function () {
                            obj.insertRow(1, parseInt(y));
                        }
                    });
                }

                if (obj.options.allowDeleteRow == true) {
                    items.push({
                        title: 'Xóa công việc',
                        onclick: function () {
                            obj.deleteRow(obj.getSelectedRows().length ? undefined : parseInt(y));
                        }
                    });
                }

                if (x) {
                    if (obj.options.allowComments == true) {
                        items.push({ type: 'line' });

                        var title = obj.records[y][x].getAttribute('title') || '';

                        items.push({
                            title: title ? obj.options.text.editComments : obj.options.text.addComments,
                            onclick: function () {
                                obj.setComments([x, y], prompt(obj.options.text.comments, title));
                            }
                        });

                        if (title) {
                            items.push({
                                title: obj.options.text.clearComments,
                                onclick: function () {
                                    obj.setComments([x, y], '');
                                }
                            });
                        }
                    }
                }
            }

            // Line
            items.push({ type: 'line' });
            return items;
        }
    });
}