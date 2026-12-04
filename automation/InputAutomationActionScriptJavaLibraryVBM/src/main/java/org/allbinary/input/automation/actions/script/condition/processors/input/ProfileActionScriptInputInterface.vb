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

    Public Interface ProfileActionScriptInputInterface
        Inherits ProfileActionScriptProcessorInterface
        Overloads Sub setInputRobotInterface(ByVal inputRobotInterface_ As InputRobotInterface)
        Overloads Function getInputRobotInterface() As InputRobotInterface
        Overloads Function getTime() As Integer
        Overloads Sub setTime(ByVal time As Integer)
    End Interface

End Namespace

