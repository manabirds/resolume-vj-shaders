/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A symmetrical wall of vertical architectural LED light tubes glides upward with bright traveling tips. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    if (abs(uv.x) < uCenterGap * 0.6 && abs(uv.y) < uCenterGap * 0.6) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * speed * 0.12, 1.0);
    float t = loopProgress * 6.2831853;
    float bass = shapedFft(audioBass, TIME, 1.5);
    
    float cellX = fract(uv.x * uTubeCount * 0.5 + 0.5) - 0.5;
    float tubeDist = abs(cellX);
    
    float flowY = uv.y + t * uDirection * 2.0;
    float seg = sin(flowY * 4.0 + bass * 3.14);
    float tubeGlow = smoothstep(uGlow, 0.0, tubeDist) * max(seg, 0.0);
    
    vec3 col = vec3(0.6, 0.9, 1.0) * tubeGlow * (1.0 + bass * 1.5);
    col = col / (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
