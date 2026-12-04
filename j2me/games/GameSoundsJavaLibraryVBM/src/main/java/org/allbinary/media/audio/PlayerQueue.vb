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

    Public Class PlayerQueue
        Public f_commonStrings As CommonStrings
        Public f_list As BasicArrayList
        Public f_max As Integer
        Public Const f_TOTAL As String = "Sounds In Queue: "

        Private Sub jfields_PlayerQueue()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal max As Integer)
            Me.jfields_PlayerQueue()
        Me.f_max = max
        End Sub
    

        Public Overridable Overloads Sub add(ByVal sound_ As Sound)
        Try
            If Not (Me.f_list.contains(sound_)) Then
                Me.f_list.add(sound_)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function process() As Boolean
        Dim sound_ As Sound = NoSound.getInstance()
        Try
            Dim played As Boolean = False
            If Me.f_list.size() > 0 Then
                sound_ = CType(Me.f_list.removeAt(0), Sound)
                If sound_ IsNot Nothing Then
                    sound_.getPlayerP().start()
                End If
                Do While Me.f_list.size() > Me.f_max
                    Me.f_list.removeAt(0)
                jcontinue1:
                Loop
                jbreak1:
                played = True
            End If
            Return played
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim resource As String = StringUtil.getInstance().f_EMPTY_STRING
            If sound_ IsNot Nothing Then
                resource = sound_.getResource()
            End If
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_commonStrings.f_EXCEPTION_LABEL).append(resource)), Me, Me.f_commonStrings.f_PROCESS)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(PlayerQueue.f_TOTAL).appendint(Me.f_list.size()))
        End Function
    End Class

End Namespace

