' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class DownloadableItemView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_downloadableItem As DownloadableItem

        Private Sub jfields_DownloadableItemView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal downloadableItem As DownloadableItem)
            Me.jfields_DownloadableItemView()
        Me.f_downloadableItem = downloadableItem
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toXmlNode")
        End If
        Dim hashMap As HashMap = Me.f_downloadableItem.toHashMap()
        Dim totalTime As Long = Me.f_downloadableItem.getValidTime().longValue()
        Dim calendar As Calendar = Calendar.getInstance()
        Dim year As Integer = calendar.[get](Calendar.f_YEAR)
        Dim month As Integer = calendar.[get](Calendar.f_MONTH)
        Dim day As Integer = calendar.[get](Calendar.f_DAY_OF_MONTH)
        Dim hour As Integer = calendar.[get](Calendar.f_HOUR)
        Dim minute As Integer = calendar.[get](Calendar.f_MINUTE)
        Dim second As Integer = calendar.[get](Calendar.f_SECOND)
        calendar.setTimeInMillis(calendar.getTimeInMillis() + totalTime)
        Dim yearDelta As Integer = calendar.[get](Calendar.f_YEAR)
        Dim monthDelta As Integer = calendar.[get](Calendar.f_MONTH)
        Dim dayDelta As Integer = calendar.[get](Calendar.f_DAY_OF_MONTH)
        Dim hourDelta As Integer = calendar.[get](Calendar.f_HOUR)
        Dim minuteDelta As Integer = calendar.[get](Calendar.f_MINUTE)
        Dim secondDelta As Integer = calendar.[get](Calendar.f_SECOND)
        hashMap.put(DownloadItemData.f_VALID_TIME_YEARS, JInteger.valueOf(yearDelta - year))
        hashMap.put(DownloadItemData.f_VALID_TIME_MONTHS, JInteger.valueOf(monthDelta - month))
        hashMap.put(DownloadItemData.f_VALID_TIME_DAYS, JInteger.valueOf(dayDelta - day))
        hashMap.put(DownloadItemData.f_VALID_TIME_HOURS, JInteger.valueOf(hourDelta - hour))
        hashMap.put(DownloadItemData.f_VALID_TIME_MINUTES, JInteger.valueOf(minuteDelta - minute))
        hashMap.put(DownloadItemData.f_VALID_TIME_SECONDS, JInteger.valueOf(secondDelta - second))
        Dim keySet As [Set] = hashMap.keySet()
        Dim node As Node = document.createElement(DownloadItemData.f_NAME)
        Dim stringUtil As StringUtil = StringUtil.getInstance()
        Dim nameArray As Object() = keySet.toArray()
        Dim size As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim name As String = CType(nameArray(index), String)
            Dim value As String = CType(hashMap.[get](name), String)
            value = stringUtil.getNonNull(value)
            node.appendChild(ModDomHelper.createNameValueNodes(document, name, value))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return node
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function view() As String
        Return Nothing
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

