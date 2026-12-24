/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Brutalist Metal Gates and Industrial Structures for Layer 3/4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uMetalContrast", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    vec2 tCircle = vec2(cos(t), sin(t));
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    p += tCircle * 0.2;
    
    vec2 q = abs(fract(p) - 0.5);
    float d = min(q.x, q.y);
    
    vec2 gridId = floor(p);
    float cellRand = fract(sin(dot(gridId, vec2(12.9898, 78.233))) * 43758.5453);
    
    float gatePos = sin(t + cellRand * 6.28) * 0.25;
    float box = max(abs(p.x - gridId.x - 0.5) - (0.35 + bass * 0.05), abs(p.y - gridId.y - 0.5) - (0.35 + gatePos));
    
    vec3 col = vec3(0.0);
    if (box > 0.0) {
        float edge = smoothstep(0.0, 0.05, box);
        col = vec3(0.05, 0.06, 0.08) * (1.0 - edge);
        float linePattern = step(0.02, d);
        col += vec3(0.1, 0.12, 0.15) * linePattern * uMetalContrast;
        
        float laserRed = step(abs(box - 0.02), 0.01) * (0.8 + bass * 1.5);
        col += vec3(1.0, 0.1, 0.2) * laserRed;
    } else {
        col = vec3(0.01, 0.01, 0.01);
        float innerGlow = smoothstep(0.3, 0.0, abs(p.x - gridId.x - 0.5)) * bass;
        col += vec3(0.0, 0.8, 1.0) * innerGlow * 0.5;
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.0, 0.05, luma);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
