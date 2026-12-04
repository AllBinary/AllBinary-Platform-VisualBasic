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

    Public Class BasicEmailQueue
        Inherits BasicQueue
        Implements EmailQueueInterface
        Public f_logUtil As LogUtil
        Public Shared f_instance As BasicEmailQueue
        Public Shared f_basicEmailQueue As BasicEmailQueue

        Shared Sub New()
            BasicEmailQueue.f_instance = New BasicEmailQueue()
        End Sub

        Private Sub jfields_BasicEmailQueue()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicEmailQueue()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicEmailQueue
        If BasicEmailQueue.f_basicEmailQueue Is Nothing Then
            BasicEmailQueue.f_basicEmailQueue = New BasicEmailQueue()
        End If
        Return BasicEmailQueue.f_basicEmailQueue
        End Function
    

        Public Overloads Overrides Function offer(ByVal emailInterface_ As EmailInterface) As Boolean
        Me.offer(CObj(emailInterface_))
        Me.post(emailInterface_)
        Return True
        End Function
    

        Public Overloads Sub remove(ByVal emailInterface_ As EmailInterface)
        Me.remove(CObj(emailInterface_))
        End Sub
    

        Public Overridable Overloads Function remove() As EmailInterface
        Return Nothing
        End Function
    

        Public Overloads Sub post(ByVal emailInterface_ As EmailInterface)
        If Me.send(emailInterface_) Then
            Me.remove(emailInterface_)
            Me.processAllUnsent()
        End If
        End Sub
    

        Public Overridable Overloads Sub processAllUnsent()
        Dim size As Integer = Me.f_queueVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim emailInterface_ As EmailInterface = CType(Me.f_queueVector.[get](index), EmailInterface)
            If Me.send(emailInterface_) Then
                Me.remove(emailInterface_)
                Me.processAllUnsent()
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function send(ByVal emailInterface_ As EmailInterface) As Boolean
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Sending: " & JR.str(emailInterface_.log()), Me, "send")
            End If
            Transport.send(emailInterface_.getMimeMessage())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Email Send Debug: " & JR.str(emailInterface_.getDebugInfo()), Me, "send")
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.put("Failed Email Send Debug: " & JR.str(emailInterface_.getDebugInfo()), Me, "send", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_EmailQueueInterface_offer_1(ByVal jp0 As EmailInterface) As Boolean Implements EmailQueueInterface.offer
            Return Me.offer(jp0)
        End Function

        Private Function jimpl_EmailQueueInterface_remove_2() As EmailInterface Implements EmailQueueInterface.remove
            Return Me.remove()
        End Function
    End Class

End Namespace

