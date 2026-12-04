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

    Public Class BasicGameResources
        Public f_logUtil As LogUtil
        Public f_RESOURCE As String
        Public f_RESOURCE_DESTROY As String
        Public Shared f_stringBuffer As StringMaker

        Shared Sub New()
            BasicGameResources.f_stringBuffer = New StringMaker()
        End Sub

        Private Sub jfields_BasicGameResources()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_RESOURCE = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_RESOURCE_DESTROY = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New()
            Me.jfields_BasicGameResources()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal ROOT As String, ByVal SIZE_ As String())
        Try
            Dim scale As Integer = GameConfigurationCentral.getInstance().f_SCALE.getValue().intValue()
            If (scale > 1) AndAlso ((scale - 1) < SIZE_.Length) Then
                Me.append(ROOT, SIZE_(scale - 1))
            Else
                Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("Invalid Value: ").appendint(scale))))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub append(ByVal ROOT As String, ByVal sizeString As String)
        Dim DESTROY As String = "_destroy"
        Dim string_ As String = Me.getString()
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(ROOT)
        BasicGameResources.f_stringBuffer.append(string_)
        BasicGameResources.f_stringBuffer.append(sizeString)
        Me.f_RESOURCE = JR.toString(BasicGameResources.f_stringBuffer)
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(ROOT)
        BasicGameResources.f_stringBuffer.append(DESTROY)
        BasicGameResources.f_stringBuffer.append(string_)
        BasicGameResources.f_stringBuffer.append(sizeString)
        Me.f_RESOURCE_DESTROY = JR.toString(BasicGameResources.f_stringBuffer)
        End Sub
    

        Public Overridable Overloads Function getString() As String
        Return GameGraphicsResourceUtil.getInstance().getName()
        End Function
    End Class

End Namespace

