using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class TransactionBookTables : BaseEntityTrans
{
    public int TransactionBookTablesId { get; set; }

    public string TransactionBookTableFullName { get; set; } = null!;

    public string TransactionBookTableEmail { get; set; } = null!;

    public string TransactionBookTableMobileNumber { get; set; } = null!;

    public DateTime TransactionBookTableDate { get; set; }
}
