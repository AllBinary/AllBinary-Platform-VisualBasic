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

    Public Class ColorAverage
        Public f_avgRed As Single
        Public f_avgGreen As Single
        Public f_avgBlue As Single
    

        Public Sub New()
        Me.setAvgRed(0)
        Me.setAvgGreen(0)
        Me.setAvgBlue(0)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("getAvgRed(): ")
        stringBuffer.appendfloat(Me.getAvgRed())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getAvgRed(): ")
        stringBuffer.appendfloat(Me.getAvgRed())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append("getAvgGreen(): ")
        stringBuffer.appendfloat(Me.getAvgGreen())
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getAvgRed() As Single
        Return Me.f_avgRed
        End Function
    

        Public Overridable Overloads Sub setAvgRed(ByVal avgRed As Single)
        Me.f_avgRed = avgRed
        End Sub
    

        Public Overridable Overloads Function getAvgGreen() As Single
        Return Me.f_avgGreen
        End Function
    

        Public Overridable Overloads Sub setAvgGreen(ByVal avgGreen As Single)
        Me.f_avgGreen = avgGreen
        End Sub
    

        Public Overridable Overloads Function getAvgBlue() As Single
        Return Me.f_avgBlue
        End Function
    

        Public Overridable Overloads Sub setAvgBlue(ByVal avgBlue As Single)
        Me.f_avgBlue = avgBlue
        End Sub
    End Class

End Namespace

