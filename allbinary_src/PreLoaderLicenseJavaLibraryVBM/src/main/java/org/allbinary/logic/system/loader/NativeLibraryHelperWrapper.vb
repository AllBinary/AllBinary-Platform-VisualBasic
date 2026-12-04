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

    Public Class NativeLibraryHelperWrapper
        Public f_libraryName As String
        Public f_loader As ClassLoader
        Public f_anyType As Object
    

        Public Sub New(ByVal libraryName As String)
        Me.setLibraryName(libraryName)
        End Sub
    

        Public Overridable Overloads Sub load()
        Dim params As Object() = New Object((1) - 1) {}
        params(0) = Me.getLibraryName()
        Dim classes As String() = New String((1) - 1) {}
        classes(0) = JR.getClass(Me.getLibraryName())
        Me.f_loader = New NativeLibraryClassLoader(ClassLoader.getSystemClassLoader())
        Dim [myClass] As String = Me.f_loader.loadClass("dynamic.NativeLibraryHelper")
        Dim constructor As Constructor = [myClass].getConstructor(classes)
        Me.f_anyType = constructor.newInstance(params)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim method_ As Method = JR.getClass(Me.f_anyType).getMethod(commonStrings_.f_LOAD, Nothing)
        method_.invoke(Me.f_anyType, Nothing)
        End Sub
    

        Public Overridable Overloads Sub unload()
        Me.f_anyType = Nothing
        Me.f_loader = Nothing
        JSystem.gc()
        JSystem.gc()
        End Sub
    

        Public Overrides Function ToString() As String
        Return "Library: " & JR.str(Me.getLibraryName())
        End Function
    

        Public Overridable Overloads Function getLibraryName() As String
        Return Me.f_libraryName
        End Function
    

        Public Overridable Overloads Sub setLibraryName(ByVal libraryName As String)
        Me.f_libraryName = libraryName
        End Sub
    End Class

End Namespace

