' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class DisplayPointScalar
        Public Shared f_instance As DisplayPointScalar

        Shared Sub New()
            DisplayPointScalar.f_instance = New DisplayPointScalar()
        End Sub
    

        Public Shared Overloads Function getInstance() As DisplayPointScalar
        Return DisplayPointScalar.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function processX(ByVal value As Integer) As Integer
        Return value
        End Function
    

        Public Overridable Overloads Function processY(ByVal value As Integer) As Integer
        Return value
        End Function
    

        Public Overridable Overloads Function process(ByVal point_ As GPoint) As GPoint
        Return point_
        End Function
    End Class

End Namespace

