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

    Public Class NativeLibraryClassLoader
        Inherits ClassLoader
        Public f_message As String

        Private Sub jfields_NativeLibraryClassLoader()
            Me.f_message = "This Class Loader Does Not Load Classes - Only For Loading and Unloading of Native Libraries"
        End Sub
    

        Public Sub New(ByVal parent As ClassLoader)
            MyBase.New(parent)
            Me.jfields_NativeLibraryClassLoader()
        
        End Sub
    End Class

End Namespace

