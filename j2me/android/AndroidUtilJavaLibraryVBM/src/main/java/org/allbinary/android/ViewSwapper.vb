' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ViewSwapper
        Public f_rootViewId As Integer
        Public f_activity As Activity
        Public f_currentMainViewId As Integer
        Public f_mainViewArray As View()
        Public f_topViewArray As View()
        Public Shared f_NULL_VIEW_ARRAY As View()

        Shared Sub New()
            ViewSwapper.f_NULL_VIEW_ARRAY = New View((0) - 1) {}
        End Sub

        Private Sub jfields_ViewSwapper()
            Me.f_currentMainViewId = -1
            Me.f_mainViewArray = ViewSwapper.f_NULL_VIEW_ARRAY
            Me.f_topViewArray = ViewSwapper.f_NULL_VIEW_ARRAY
        End Sub
    

        Public Sub New(ByVal activity As Activity, ByVal rootViewId As Integer)
            Me.jfields_ViewSwapper()
        Me.f_activity = activity
        Me.f_rootViewId = rootViewId
        End Sub
    

        Public Overridable Overloads Sub setMainViews(ByVal viewArray As View())
        Me.f_mainViewArray = viewArray
        End Sub
    

        Public Overridable Overloads Sub setTopViewArray(ByVal topViewArray As View())
        Me.f_topViewArray = topViewArray
        End Sub
    

        Public Overridable Overloads Sub setMainView(ByVal id_ As Integer)
        Dim viewGroup As ViewGroup = CType(Me.f_activity.findViewById(Me.f_rootViewId), ViewGroup)
        If id_ <> Me.f_currentMainViewId Then
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_topViewArray.Length
                viewGroup.removeView(Me.f_topViewArray(index))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_mainViewArray.Length
                If id_ <> Me.f_mainViewArray(index).getId() Then
                    viewGroup.removeView(Me.f_mainViewArray(index))
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_mainViewArray.Length
                If id_ = Me.f_mainViewArray(index).getId() Then
                    viewGroup.addView(Me.f_mainViewArray(index))
                    Me.f_currentMainViewId = id_
                End If
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_topViewArray.Length
                viewGroup.addView(Me.f_topViewArray(index))
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
        End If
        End Sub
    End Class

End Namespace

