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

    Public Class StatesView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_StatesView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_StatesView()
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim node_ As Node = document_.createElement(StreetAddressData.f_STATES)
            Dim statesFile As String = JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_LINEDATAPATH) & "states.txt"
            Dim lineReader_ As LineReader = New LineReader(statesFile)
            Do While lineReader_.hasNext()
                Dim [option] As String = lineReader_.[next]()
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, StreetAddressData.f_STATE, [option]))
            jcontinue1:
            Loop
            jbreak1:
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

