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

    Public Class NoScoreable
        Inherits Scoreable
        Public Shared f_SINGLETON As NoScoreable

        Shared Sub New()
            NoScoreable.f_SINGLETON = New NoScoreable()
        End Sub
    

        Public Shared Overloads Function getInstance() As NoScoreable
        Return NoScoreable.f_SINGLETON
        End Function
    

        Public Sub New()
            MyBase.New(0)
        
        End Sub
    

        Public Overloads Overrides Sub addPoints(ByVal points As Integer)
        End Sub
    

        Public Overloads Overrides Sub removePoints(ByVal points As Integer)
        End Sub
    End Class

End Namespace

