using Nixill.JSON.Modules;
using Nixill.JSON.Exceptions;
using Nixill.JSON.Structure;

// void PrintTokens(string data)
// {
//   foreach (var token in JTokenizer.Tokenize(data))
//   {
//     Console.WriteLine(token);
//   }
// }

string data =
// """
// {"bustime-response":{"prd":[]}}

// """;

"""
{
  // comments
  unquoted: 'and you can quote me on that',
  singleQuotes: 'I can use "double quotes" here',
  lineBreaks: "Look, Mom! \
No \\n's!",
  hexadecimal: 0xdecaf,
  leadingDecimalPoint: .8675309, andTrailing: 8675309.,
  positiveSign: +1,
  trailingComma: 'in objects', andIn: ['arrays',],
  "backwardsCompatible": "with JSON",
}
""";

// """
// {"bustime-response":{"prd":[{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 7 MILE RD N","stpid":"3200","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:43","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 8 MILE RD","stpid":"3086","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:45","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 9 MILE RD","stpid":"3092","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:48","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 10 MILE RD","stpid":"3099","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:51","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 12 MILE RD","stpid":"3111","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:56","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 13 MILE RD","stpid":"3118","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 13:58","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + MASONIC","stpid":"3119","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:00","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 15 MILE RD","stpid":"3128","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:03","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + METRO PARKWAY","stpid":"3134","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:10","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + CROCKER","stpid":"3147","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:13","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + HALL RD","stpid":"3160","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:21","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 22 MILE RD","stpid":"3168","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:24","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + VERGOTE","stpid":"3172","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Southbound","des":"23 Mile","prdtm":"20250912 14:26","tablockid":null,"tatripid":"2121020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + 22 MILE RD","stpid":"3215","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Northbound","des":"Detroit","prdtm":"20250912 14:53","tablockid":null,"tatripid":"1188020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + HALL RD","stpid":"3222","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Northbound","des":"Detroit","prdtm":"20250912 14:57","tablockid":null,"tatripid":"1188020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"MAIN + CASS","stpid":"3235","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Northbound","des":"Detroit","prdtm":"20250912 15:03","tablockid":null,"tatripid":"1188020","zone":null},{"tmstmp":null,"typ":null,"stpnm":"GRATIOT + S NUNNELLY","stpid":"3245","vid":"3650","dstp":null,"rt":"563","rtdd":"563","rtdir":"Northbound","des":"Detroit","prdtm":"20250912 15:07","tablockid":null,"tatripid":"1188020","zone":null}]}}
// """;

// // Deliberately erroneous example:
// """
// {
//   // comments
//   unquoted: 'and you can quote me on that',
//   singleQuotes: 'I can use "double quotes" here',
//   lineBreaks: "Look, Mom! \
// No \\n's!",
//   hexadecimal: 0xdecaf,
//   leadingDecimalPoint: .8675309, andTrailing: 8675309.,
//   positiveSign: +1,
//   trailingComma: 'in objects', andIn: ['arrays',],
//   "backwardsCompatible": "with JSON",
// """;

JItem item = JParser.Parse(data);