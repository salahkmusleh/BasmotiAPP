using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class TransactionNewsletters : BaseEntityTrans
{
    public int TransactionNewslettersId { get; set; }

    public string TransactionNewsletterEmail { get; set; } = null!;
}
