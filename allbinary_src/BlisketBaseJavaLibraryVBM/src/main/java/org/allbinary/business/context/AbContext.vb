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

    Public Class AbContext
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext

        Private Sub jfields_AbContext()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_AbContext()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_propertiesHashMap = propertiesHashMap
        Me.f_pageContext = pageContext
        End Sub
    

        Public Overridable Overloads Function getWeblisketSession() As WeblisketSessionInterface
        Return New WeblisketSession(Me.f_propertiesHashMap, Me.f_pageContext)
        End Function
    

        Public Overridable Overloads Function getPageContext() As PageContext
        Return Me.f_pageContext
        End Function
    

        Public Overridable Overloads Function getPropertiesHashMap() As HashMap
        Return Me.f_propertiesHashMap
        End Function
    End Class

End Namespace

