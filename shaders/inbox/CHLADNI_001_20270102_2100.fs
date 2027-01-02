/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Acoustic Chladni standing-wave resonance filaments gather into intricate geometric nodal lines across a pitch-black plate, reacting to invisible vibrational frequencies. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float n = uModeN + sin(t) * 0.5;
    float m = uModeM + cos(t) * 0.5;
    
    float x = uv.x;
    float y = uv.y;
    float f = cos(n * PI * x) * cos(m * PI * y) - cos(m * PI * x) * cos(n * PI * y);
    
    vec2 grad = vec2(
        -n * PI * sin(n * PI * x) * cos(m * PI * y) + m * PI * sin(m * PI * x) * cos(n * PI * y),
        -m * PI * cos(n * PI * x) * sin(m * PI * y) + n * PI * cos(m * PI * x) * sin(n * PI * y)
    );
    
    float d = abs(f) / max(length(grad), 0.0001);
    float filament = smoothstep(uLineWidth, 0.0, d);
    
    float audioBoost = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.2, 0.8, 1.0) * filament * (1.0 + 2.0 * audioBoost);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
