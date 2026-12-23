/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines and pulse overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.001, "MAX": 0.05 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (3.14159 / 4.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    
    vec2 r1 = uv - p1;
    vec2 r2 = uv - p2;
    float potential = dot(r1, r1) / (dot(r2, r2) + 0.001);
    float field = sin(log(abs(potential) + 0.001) * uFieldDensity + tCircle.x * uPulseRate);
    
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float line = smoothstep(0.9, 1.0, abs(field));
    
    vec3 col = vec3(0.0, 0.7, 1.0) * line * (1.0 + audio * 2.0);
    col += vec3(0.8, 0.2, 1.0) * (uGlow / (abs(field) + 0.01));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
