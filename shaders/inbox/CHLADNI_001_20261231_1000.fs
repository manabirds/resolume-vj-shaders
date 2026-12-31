/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine acoustic nodal filaments trace crisp zero-crossing Chladni resonance patterns against pitch blackness as smooth modal transitions morph between intricate harmonic geometries.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale * 3.14159265;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float n = uModeN + sin(t) * 1.0;
    float m = uModeM + cos(t) * 1.0;
    
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    // Chladni formula: f = a*sin(n*pi*x)*sin(m*pi*y) + b*sin(m*pi*x)*sin(n*pi*y)
    float x = uv.x;
    float y = uv.y;
    float f = sin(n * x) * sin(m * y) - sin(m * x) * sin(n * y);
    
    vec2 grad = vec2(
        n * cos(n * x) * sin(m * y) - m * cos(m * x) * sin(n * y),
        m * sin(n * x) * cos(m * y) - n * sin(m * x) * cos(n * y)
    );
    
    float gradLen = max(length(grad), 0.0001);
    float lineDist = abs(f) / gradLen;
    
    float filament = smoothstep(uLineWidth + audioMod * 0.05, 0.0, lineDist);
    vec3 col = vec3(0.1, 0.7, 1.0) * filament * 1.5;
    col += vec3(0.9, 0.9, 1.0) * smoothstep(0.005, 0.0, lineDist);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
