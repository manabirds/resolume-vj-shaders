/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Chladni 2D standing-wave resonance filaments form intricate geometric nodal patterns across a black background. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = uv * uScale * 3.14159265;
    
    float n = uModeN + sin(t * 0.5) * shapeAudio(uAudioSub) * 2.0;
    float m = uModeM + cos(t * 0.5) * shapeAudio(uAudioSub) * 2.0;
    
    float f = 1.0 * sin(n * p.x) * sin(m * p.y) + 1.0 * sin(m * p.x) * sin(n * p.y);
    vec2 grad = vec2(
        n * cos(n * p.x) * sin(m * p.y) + m * cos(m * p.x) * sin(n * p.y),
        m * sin(n * p.x) * cos(m * p.y) + n * sin(m * p.x) * cos(n * p.y)
    );
    float gradLen = max(length(grad), 0.0001);
    float lineDist = abs(f) / gradLen;
    
    float intensity = smoothstep(uLineWidth, 0.0, lineDist);
    vec3 col = vec3(0.05, 0.8, 1.0) * intensity;
    col += vec3(0.8, 0.2, 0.9) * intensity * (0.5 + 0.5 * sin(p.x + t));
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
