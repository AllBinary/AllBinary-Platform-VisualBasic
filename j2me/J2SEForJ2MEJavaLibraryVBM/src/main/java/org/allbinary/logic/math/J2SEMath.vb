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

    Public Class J2SEMath
        Public Shared f_instance As J2SEMath

        Shared Sub New()
            J2SEMath.f_instance = New J2SEMath()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As J2SEMath
        Return J2SEMath.f_instance
        End Function
    

        Public Overridable Overloads Function round(ByVal value As Single) As Integer
        Return JMath.round(value)
        End Function
    

        Public Overridable Overloads Function abs(ByVal value As Single) As Single
        Return If((value < 0), -(value), value)
        End Function
    

        Public Overridable Overloads Function absdouble(ByVal value As Double) As Double
        Return If((value < 0), -(value), value)
        End Function
    End Class

End Namespace

