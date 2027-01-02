/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A complex triply-periodic minimal surface twists through space, glowing intensely along its thin rim boundaries.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
    float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
    return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

float gyroidField(vec3 p, float scale) {
    vec3 q = p * scale;
    return abs(dot(sin(q), cos(q.zxy))) / max(scale, 0.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    
    vec3 ro = vec3(0.0, 0.0, -3.5);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    float d = 0.0;
    float th = uThickness + bass * 0.05;
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * d;
        p.xy *= mat2(cos(t * 0.3), -sin(t * 0.3), sin(t * 0.3), cos(t * 0.3));
        float dist = gyroidField(p, uScale) - th;
        if(abs(dist) < 0.005 || d > 6.0) break;
        d += dist * 0.6;
    }
    
    vec3 col = vec3(0.0);
    if(d < 6.0) {
        float rim = 1.0 / (d * d * 0.5 + 0.2);
        col = vec3(0.2, 0.8, 1.0) * rim * uGlow;
    }
    
    col = col / (1.0 + col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * alpha, alpha);
}
