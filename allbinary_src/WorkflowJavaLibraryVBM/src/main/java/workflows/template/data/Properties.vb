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

    Public Class Properties
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_Properties()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_Properties()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF("Start/Tag", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Overridable Overloads Function getPropertiesHashMap() As HashMap
        Return Me.f_propertiesHashMap
        End Function
    

        Public Overridable Overloads Function doEndTag() As Integer
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF("Tag Ended", Me, "doEndTag")
        End If
        Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
        Return TagSupport.f_EVAL_PAGE
        End Function
    End Class

End Namespace

