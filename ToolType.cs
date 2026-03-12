using System;
using System.Xml.Serialization;
using HSMAdvisorDatabase.ToolDataBase;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002C RID: 44
	public class ToolType
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00008939 File Offset: 0x00006B39
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x00008941 File Offset: 0x00006B41
		[XmlIgnore]
		public string Name_Translated { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000894A File Offset: 0x00006B4A
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x00008952 File Offset: 0x00006B52
		[XmlIgnore]
		public string Short_name_Translated { get; set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000895B File Offset: 0x00006B5B
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x00008963 File Offset: 0x00006B63
		[XmlIgnore]
		public ToolMaterial ShankMaterial { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0000896C File Offset: 0x00006B6C
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00008974 File Offset: 0x00006B74
		[XmlElement(ElementName = "name")]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0000897D File Offset: 0x00006B7D
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00008985 File Offset: 0x00006B85
		[XmlElement(ElementName = "short_name")]
		[JsonProperty(PropertyName = "short_name")]
		public string Short_name { get; set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0000898E File Offset: 0x00006B8E
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00008996 File Offset: 0x00006B96
		[XmlElement(ElementName = "type")]
		[JsonProperty(PropertyName = "type")]
		public string _Type { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000899F File Offset: 0x00006B9F
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x000089AE File Offset: 0x00006BAE
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolTypeNames Type
		{
			get
			{
				return Parse.StringToEnum<Enums.ToolTypeNames>(this._Type, Enums.ToolTypeNames.Unknown);
			}
			set
			{
				this._Type = value.ToString();
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x000089C3 File Offset: 0x00006BC3
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x000089CB File Offset: 0x00006BCB
		[XmlElement(ElementName = "subtype")]
		[JsonProperty(PropertyName = "subtype")]
		public string _Subtype { get; set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000089D4 File Offset: 0x00006BD4
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x000089E2 File Offset: 0x00006BE2
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolSubTypeNames Subtype
		{
			get
			{
				return Parse.StringToEnum<Enums.ToolSubTypeNames>(this._Subtype, Enums.ToolSubTypeNames.Unknown);
			}
			set
			{
				this._Subtype = value.ToString();
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x000089F7 File Offset: 0x00006BF7
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x000089FF File Offset: 0x00006BFF
		[XmlElement(ElementName = "sfm")]
		[JsonProperty(PropertyName = "sfm")]
		public string _Sfm { get; set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00008A08 File Offset: 0x00006C08
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x00008A1E File Offset: 0x00006C1E
		[XmlIgnore]
		[JsonIgnore]
		public double Sfm
		{
			get
			{
				return Parse.ToDouble(this._Sfm, 0.0);
			}
			set
			{
				this._Sfm = Parse.ToString(value);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00008A2C File Offset: 0x00006C2C
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x00008A34 File Offset: 0x00006C34
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00008A3D File Offset: 0x00006C3D
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00008A53 File Offset: 0x00006C53
		[XmlIgnore]
		[JsonIgnore]
		public double Ipt
		{
			get
			{
				return Parse.ToDouble(this._Ipt, 0.0);
			}
			set
			{
				this._Ipt = Parse.ToString(value);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00008A61 File Offset: 0x00006C61
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x00008A69 File Offset: 0x00006C69
		[XmlElement(ElementName = "usage")]
		[JsonProperty(PropertyName = "usage")]
		public string Usage { get; set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00008A72 File Offset: 0x00006C72
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00008A7A File Offset: 0x00006C7A
		[XmlElement(ElementName = "id")]
		[JsonProperty(PropertyName = "id")]
		public string _Id { get; set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00008A83 File Offset: 0x00006C83
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00008A98 File Offset: 0x00006C98
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolTypes Id
		{
			get
			{
				return Parse.IntToEnum<Enums.ToolTypes>(Parse.ToInteger(this._Id, 0));
			}
			set
			{
				this._Id = Parse.EnumToInt(value).ToString();
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00008ABE File Offset: 0x00006CBE
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00008AC6 File Offset: 0x00006CC6
		[XmlElement(ElementName = "priority")]
		[JsonProperty(PropertyName = "priority")]
		public string _Priority { get; set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00008ACF File Offset: 0x00006CCF
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00008AE5 File Offset: 0x00006CE5
		[XmlIgnore]
		[JsonIgnore]
		public double Priority
		{
			get
			{
				return Parse.ToDouble(this._Priority, 0.0);
			}
			set
			{
				this._Priority = Parse.ToString(value);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00008AF3 File Offset: 0x00006CF3
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00008AFB File Offset: 0x00006CFB
		[XmlElement(ElementName = "forming")]
		[JsonProperty(PropertyName = "forming")]
		public string _Forming { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00008B04 File Offset: 0x00006D04
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00008B11 File Offset: 0x00006D11
		[XmlIgnore]
		[JsonIgnore]
		public bool Forming
		{
			get
			{
				return Parse.ToBoolean(this._Forming);
			}
			set
			{
				this._Forming = Parse.ToString(value);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00008B1F File Offset: 0x00006D1F
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00008B27 File Offset: 0x00006D27
		[XmlElement(ElementName = "tool_len")]
		[JsonProperty(PropertyName = "tool_len")]
		public string _Tool_len { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00008B30 File Offset: 0x00006D30
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00008B46 File Offset: 0x00006D46
		[XmlIgnore]
		[JsonIgnore]
		public double Tool_len
		{
			get
			{
				return Parse.ToDouble(this._Tool_len, 0.0);
			}
			set
			{
				this._Tool_len = Parse.ToString(value);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00008B54 File Offset: 0x00006D54
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00008B5C File Offset: 0x00006D5C
		[XmlElement(ElementName = "flute_len")]
		[JsonProperty(PropertyName = "flute_len")]
		public string _Flute_len { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00008B65 File Offset: 0x00006D65
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00008B7B File Offset: 0x00006D7B
		[XmlIgnore]
		[JsonIgnore]
		public double Flute_len
		{
			get
			{
				return Parse.ToDouble(this._Flute_len, 0.0);
			}
			set
			{
				this._Flute_len = Parse.ToString(value);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00008B89 File Offset: 0x00006D89
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00008B91 File Offset: 0x00006D91
		[XmlElement(ElementName = "flute_len_min")]
		[JsonProperty(PropertyName = "flute_len_min")]
		public string _Flute_len_min { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00008B9A File Offset: 0x00006D9A
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00008BB0 File Offset: 0x00006DB0
		[XmlIgnore]
		[JsonIgnore]
		public double Flute_len_min
		{
			get
			{
				return Parse.ToDouble(this._Flute_len_min, 0.0);
			}
			set
			{
				this._Flute_len_min = Parse.ToString(value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00008BBE File Offset: 0x00006DBE
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x00008BC6 File Offset: 0x00006DC6
		[XmlElement(ElementName = "flute_len_max")]
		[JsonProperty(PropertyName = "flute_len_max")]
		public string _Flute_len_max { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00008BCF File Offset: 0x00006DCF
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00008BE5 File Offset: 0x00006DE5
		[XmlIgnore]
		[JsonIgnore]
		public double Flute_len_max
		{
			get
			{
				return Parse.ToDouble(this._Flute_len_max, 0.0);
			}
			set
			{
				this._Flute_len_max = Parse.ToString(value);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00008BF3 File Offset: 0x00006DF3
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00008BFB File Offset: 0x00006DFB
		[XmlElement(ElementName = "corner_radius")]
		[JsonProperty(PropertyName = "corner_radius")]
		public string _Corner_radius { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00008C04 File Offset: 0x00006E04
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00008C1A File Offset: 0x00006E1A
		[XmlIgnore]
		[JsonIgnore]
		public double Corner_radius
		{
			get
			{
				return Parse.ToDouble(this._Corner_radius, 0.0);
			}
			set
			{
				this._Corner_radius = Parse.ToString(value);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00008C28 File Offset: 0x00006E28
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00008C30 File Offset: 0x00006E30
		[XmlElement(ElementName = "diameter")]
		[JsonProperty(PropertyName = "diameter")]
		public string _Diameter { get; set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00008C39 File Offset: 0x00006E39
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00008C4F File Offset: 0x00006E4F
		[XmlIgnore]
		[JsonIgnore]
		public double Diameter
		{
			get
			{
				return Parse.ToDouble(this._Diameter, 0.0);
			}
			set
			{
				this._Diameter = Parse.ToString(value);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00008C5D File Offset: 0x00006E5D
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00008C65 File Offset: 0x00006E65
		[XmlElement(ElementName = "flute_factor")]
		[JsonProperty(PropertyName = "flute_factor")]
		public string _Flute_factor { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00008C6E File Offset: 0x00006E6E
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00008C84 File Offset: 0x00006E84
		[XmlIgnore]
		[JsonIgnore]
		public double Flute_factor
		{
			get
			{
				return Parse.ToDouble(this._Flute_factor, 0.0);
			}
			set
			{
				this._Flute_factor = Parse.ToString(value);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00008C92 File Offset: 0x00006E92
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00008C9A File Offset: 0x00006E9A
		[XmlElement(ElementName = "slot_ipt_factor")]
		[JsonProperty(PropertyName = "slot_ipt_factor")]
		public string _Slot_ipt_factor { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00008CA3 File Offset: 0x00006EA3
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00008CB9 File Offset: 0x00006EB9
		[XmlIgnore]
		[JsonIgnore]
		public double Slot_ipt_factor
		{
			get
			{
				return Parse.ToDouble(this._Slot_ipt_factor, 0.0);
			}
			set
			{
				this._Slot_ipt_factor = Parse.ToString(value);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00008CC7 File Offset: 0x00006EC7
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00008CCF File Offset: 0x00006ECF
		[XmlElement(ElementName = "slot_sfm_factor")]
		[JsonProperty(PropertyName = "slot_sfm_factor")]
		public string _Slot_sfm_factor { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00008CD8 File Offset: 0x00006ED8
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00008CEE File Offset: 0x00006EEE
		[XmlIgnore]
		[JsonIgnore]
		public double Slot_sfm_factor
		{
			get
			{
				return Parse.ToDouble(this._Slot_sfm_factor, 0.0);
			}
			set
			{
				this._Slot_sfm_factor = Parse.ToString(value);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00008CFC File Offset: 0x00006EFC
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00008D04 File Offset: 0x00006F04
		[XmlElement(ElementName = "default_len")]
		[JsonProperty(PropertyName = "default_len")]
		public string _Default_len { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00008D0D File Offset: 0x00006F0D
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00008D23 File Offset: 0x00006F23
		[XmlIgnore]
		[JsonIgnore]
		public double Default_len
		{
			get
			{
				return Parse.ToDouble(this._Default_len, 0.0);
			}
			set
			{
				this._Default_len = Parse.ToString(value);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00008D31 File Offset: 0x00006F31
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00008D39 File Offset: 0x00006F39
		[XmlElement(ElementName = "default_flute_len")]
		[JsonProperty(PropertyName = "default_flute_len")]
		public string _Default_flute_len { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00008D42 File Offset: 0x00006F42
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00008D58 File Offset: 0x00006F58
		[XmlIgnore]
		[JsonIgnore]
		public double Default_flute_len
		{
			get
			{
				return Parse.ToDouble(this._Default_flute_len, 0.0);
			}
			set
			{
				this._Default_flute_len = Parse.ToString(value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00008D66 File Offset: 0x00006F66
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00008D6E File Offset: 0x00006F6E
		[XmlElement(ElementName = "shank_dia")]
		[JsonProperty(PropertyName = "shank_dia")]
		public string _Shank_dia { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00008D77 File Offset: 0x00006F77
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00008D8D File Offset: 0x00006F8D
		[XmlIgnore]
		[JsonIgnore]
		public double Shank_dia
		{
			get
			{
				return Parse.ToDouble(this._Shank_dia, 0.0);
			}
			set
			{
				this._Shank_dia = Parse.ToString(value);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00008D9B File Offset: 0x00006F9B
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x00008DA3 File Offset: 0x00006FA3
		[XmlElement(ElementName = "slot_doc")]
		[JsonProperty(PropertyName = "slot_doc")]
		public string _Slot_doc { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00008DAC File Offset: 0x00006FAC
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00008DC2 File Offset: 0x00006FC2
		[XmlIgnore]
		[JsonIgnore]
		public double Slot_doc
		{
			get
			{
				return Parse.ToDouble(this._Slot_doc, 0.0);
			}
			set
			{
				this._Slot_doc = Parse.ToString(value);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00008DD0 File Offset: 0x00006FD0
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00008DD8 File Offset: 0x00006FD8
		[XmlElement(ElementName = "side_doc")]
		[JsonProperty(PropertyName = "side_doc")]
		public string _Side_doc { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00008DE1 File Offset: 0x00006FE1
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00008DF7 File Offset: 0x00006FF7
		[XmlIgnore]
		[JsonIgnore]
		public double Side_doc
		{
			get
			{
				return Parse.ToDouble(this._Side_doc, 0.0);
			}
			set
			{
				this._Side_doc = Parse.ToString(value);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00008E05 File Offset: 0x00007005
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00008E0D File Offset: 0x0000700D
		[XmlElement(ElementName = "side_woc")]
		[JsonProperty(PropertyName = "side_woc")]
		public string _Side_woc { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00008E16 File Offset: 0x00007016
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00008E2C File Offset: 0x0000702C
		[XmlIgnore]
		[JsonIgnore]
		public double Side_woc
		{
			get
			{
				return Parse.ToDouble(this._Side_woc, 0.0);
			}
			set
			{
				this._Side_woc = Parse.ToString(value);
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00008E3A File Offset: 0x0000703A
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00008E42 File Offset: 0x00007042
		[XmlElement(ElementName = "depth")]
		[JsonProperty(PropertyName = "depth")]
		public string _Depth { get; set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00008E4B File Offset: 0x0000704B
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x00008E61 File Offset: 0x00007061
		[XmlIgnore]
		[JsonIgnore]
		public double Depth
		{
			get
			{
				return Parse.ToDouble(this._Depth, 0.0);
			}
			set
			{
				this._Depth = Parse.ToString(value);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00008E6F File Offset: 0x0000706F
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00008E77 File Offset: 0x00007077
		[XmlElement(ElementName = "pilot_size")]
		[JsonProperty(PropertyName = "pilot_size")]
		public string _Pilot_size { get; set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00008E80 File Offset: 0x00007080
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00008E96 File Offset: 0x00007096
		[XmlIgnore]
		[JsonIgnore]
		public double Pilot_size
		{
			get
			{
				return Parse.ToDouble(this._Pilot_size, 0.0);
			}
			set
			{
				this._Pilot_size = Parse.ToString(value);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00008EA4 File Offset: 0x000070A4
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00008EAC File Offset: 0x000070AC
		[XmlElement(ElementName = "ramp_angle")]
		[JsonProperty(PropertyName = "ramp_angle")]
		public string _Ramp_angle { get; set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00008EB5 File Offset: 0x000070B5
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00008ECB File Offset: 0x000070CB
		[XmlIgnore]
		[JsonIgnore]
		public double Ramp_angle
		{
			get
			{
				return Parse.ToDouble(this._Ramp_angle, 0.0);
			}
			set
			{
				this._Ramp_angle = Parse.ToString(value);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00008ED9 File Offset: 0x000070D9
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x00008EE1 File Offset: 0x000070E1
		[XmlElement(ElementName = "ramp_angle_feed_factor")]
		[JsonProperty(PropertyName = "ramp_angle_feed_factor")]
		public string _Ramp_angle_feed_factor { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00008EEA File Offset: 0x000070EA
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x00008F00 File Offset: 0x00007100
		[XmlIgnore]
		[JsonIgnore]
		public double Ramp_angle_feed_factor
		{
			get
			{
				return Parse.ToDouble(this._Ramp_angle_feed_factor, 0.0);
			}
			set
			{
				this._Ramp_angle_feed_factor = Parse.ToString(value);
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00008F0E File Offset: 0x0000710E
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x00008F16 File Offset: 0x00007116
		[XmlElement(ElementName = "max_ramp_angle")]
		[JsonProperty(PropertyName = "max_ramp_angle")]
		public string _Max_ramp_angle { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00008F1F File Offset: 0x0000711F
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x00008F35 File Offset: 0x00007135
		[XmlIgnore]
		[JsonIgnore]
		public double Max_ramp_angle
		{
			get
			{
				return Parse.ToDouble(this._Max_ramp_angle, 0.0);
			}
			set
			{
				this._Max_ramp_angle = Parse.ToString(value);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00008F43 File Offset: 0x00007143
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x00008F4B File Offset: 0x0000714B
		[XmlElement(ElementName = "max_ramp_angle_feed")]
		[JsonProperty(PropertyName = "max_ramp_angle_feed")]
		public string _Max_ramp_angle_feed { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00008F54 File Offset: 0x00007154
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x00008F6A File Offset: 0x0000716A
		[XmlIgnore]
		[JsonIgnore]
		public double Max_ramp_angle_feed
		{
			get
			{
				return Parse.ToDouble(this._Max_ramp_angle_feed, 0.0);
			}
			set
			{
				this._Max_ramp_angle_feed = Parse.ToString(value);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00008F78 File Offset: 0x00007178
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x00008F80 File Offset: 0x00007180
		[XmlElement(ElementName = "helix")]
		[JsonProperty(PropertyName = "helix")]
		public string _Helix { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00008F89 File Offset: 0x00007189
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x00008F9F File Offset: 0x0000719F
		[XmlIgnore]
		[JsonIgnore]
		public double Helix
		{
			get
			{
				return Parse.ToDouble(this._Helix, 0.0);
			}
			set
			{
				this._Helix = Parse.ToString(value);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x00008FAD File Offset: 0x000071AD
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00008FB5 File Offset: 0x000071B5
		[XmlElement(ElementName = "leadangle")]
		[JsonProperty(PropertyName = "leadangle")]
		public string _Leadangle { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00008FBE File Offset: 0x000071BE
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00008FD4 File Offset: 0x000071D4
		[XmlIgnore]
		[JsonIgnore]
		public double Leadangle
		{
			get
			{
				return Parse.ToDouble(this._Leadangle, 0.0);
			}
			set
			{
				this._Leadangle = Parse.ToString(value);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00008FE2 File Offset: 0x000071E2
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x00008FEA File Offset: 0x000071EA
		[XmlElement(ElementName = "leadangle_mode")]
		[JsonProperty(PropertyName = "leadangle_mode")]
		public string _Leadangle_mode { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00008FF3 File Offset: 0x000071F3
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x00009001 File Offset: 0x00007201
		[XmlIgnore]
		[JsonIgnore]
		public int Leadangle_mode
		{
			get
			{
				return Parse.ToInteger(this._Leadangle_mode, 0);
			}
			set
			{
				this._Leadangle_mode = Parse.ToString(value);
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0000900F File Offset: 0x0000720F
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x00009017 File Offset: 0x00007217
		[XmlElement(ElementName = "ipr_mode")]
		[JsonProperty(PropertyName = "ipr_mode")]
		public string _Ipr_mode { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00009020 File Offset: 0x00007220
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x0000902D File Offset: 0x0000722D
		[XmlIgnore]
		[JsonIgnore]
		public bool Ipr_mode
		{
			get
			{
				return Parse.ToBoolean(this._Ipr_mode);
			}
			set
			{
				this._Ipr_mode = Parse.ToString(value);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0000903B File Offset: 0x0000723B
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00009043 File Offset: 0x00007243
		[XmlElement(ElementName = "pitch")]
		[JsonProperty(PropertyName = "pitch")]
		public string _Pitch { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0000904C File Offset: 0x0000724C
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00009062 File Offset: 0x00007262
		[XmlIgnore]
		[JsonIgnore]
		public double Pitch
		{
			get
			{
				return Parse.ToDouble(this._Pitch, 0.0);
			}
			set
			{
				this._Pitch = Parse.ToString(value);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00009070 File Offset: 0x00007270
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00009078 File Offset: 0x00007278
		[XmlElement(ElementName = "peck")]
		[JsonProperty(PropertyName = "peck")]
		public string _Peck { get; set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00009081 File Offset: 0x00007281
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00009097 File Offset: 0x00007297
		[XmlIgnore]
		[JsonIgnore]
		public double Peck
		{
			get
			{
				return Parse.ToDouble(this._Peck, 0.0);
			}
			set
			{
				this._Peck = Parse.ToString(value);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x000090A5 File Offset: 0x000072A5
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x000090AD File Offset: 0x000072AD
		[XmlElement(ElementName = "flutes")]
		[JsonProperty(PropertyName = "flutes")]
		public string _Flutes { get; set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x000090B6 File Offset: 0x000072B6
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x000090C4 File Offset: 0x000072C4
		[XmlIgnore]
		[JsonIgnore]
		public int Flutes
		{
			get
			{
				return Parse.ToInteger(this._Flutes, 0);
			}
			set
			{
				this._Flutes = Parse.ToString(value);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x000090D2 File Offset: 0x000072D2
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x000090DA File Offset: 0x000072DA
		[XmlElement(ElementName = "shank_material_id")]
		[JsonProperty(PropertyName = "shank_material_id")]
		public string _Shank_material_id { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x000090E3 File Offset: 0x000072E3
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x000090F8 File Offset: 0x000072F8
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolMaterials Shank_material_id
		{
			get
			{
				return Parse.IntToEnum<Enums.ToolMaterials>(Parse.ToInteger(this._Shank_material_id, 0));
			}
			set
			{
				this._Shank_material_id = Parse.EnumToInt(value).ToString();
			}
		}
	}
}
