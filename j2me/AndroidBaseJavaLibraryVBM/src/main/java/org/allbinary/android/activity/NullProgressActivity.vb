' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullProgressActivity
        Implements ProgressActivityInterface
        Public Shared f_NULL_PROGRESS_ACTIVITY As NullProgressActivity

        Shared Sub New()
            NullProgressActivity.f_NULL_PROGRESS_ACTIVITY = New NullProgressActivity()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub runOnUiThread(ByVal action As Runnable)
        End Sub
    

        Public Overridable Overloads Sub onDismissTitleProgressBar()
        End Sub
    

        Public Overridable Overloads Sub onShowTitleProgressBar(ByVal value As Integer, ByVal indeterminate As Boolean)
        End Sub
    

        Public Overridable Overloads Sub onTitleProgressBarSetProgress(ByVal value As Integer)
        End Sub

        Private Sub jimpl_ProgressActivityInterface_runOnUiThread_1(ByVal jp0 As Runnable) Implements ProgressActivityInterface.runOnUiThread
            Me.runOnUiThread(jp0)
        End Sub

        Private Sub jimpl_ProgressActivityInterface_onDismissTitleProgressBar_2() Implements ProgressActivityInterface.onDismissTitleProgressBar
            Me.onDismissTitleProgressBar()
        End Sub

        Private Sub jimpl_ProgressActivityInterface_onShowTitleProgressBar_3(ByVal jp0 As Integer, ByVal jp1 As Boolean) Implements ProgressActivityInterface.onShowTitleProgressBar
            Me.onShowTitleProgressBar(jp0, jp1)
        End Sub

        Private Sub jimpl_ProgressActivityInterface_onTitleProgressBarSetProgress_4(ByVal jp0 As Integer) Implements ProgressActivityInterface.onTitleProgressBarSetProgress
            Me.onTitleProgressBarSetProgress(jp0)
        End Sub
    End Class

End Namespace

