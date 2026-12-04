' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class LayerUtil
        Public Const f_HASHTABLE As String = "Hashtable: "

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function toString(ByVal hashtable_ As ABHashtable, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(LayerUtil.f_HASHTABLE)
        stringBuffer.append(StringUtil.getInstance().toString(hashtable_))
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.appendint(x)
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.appendint(y)
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.appendint(z)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

