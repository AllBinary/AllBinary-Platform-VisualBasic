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

    Public Class NoTimeDelayHelper
        Inherits TimeDelayHelper
        Public Shared f_SINGLETON As NoTimeDelayHelper

        Shared Sub New()
            NoTimeDelayHelper.f_SINGLETON = New NoTimeDelayHelper()
        End Sub
    

        Public Sub New()
            MyBase.New(0)
        
        End Sub
    

        Public Overloads Overrides Function isTimeTNT() As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Function isTimeSinceTNT(ByVal delay As Integer) As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Function isTime(ByVal currentTime As Long) As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Function isTimeSince(ByVal delay As Integer, ByVal currentTime As Long) As Boolean
        Return True
        End Function
    End Class

End Namespace

