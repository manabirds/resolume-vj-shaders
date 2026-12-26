/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Precision-milled concentric chronograph bezels, ratcheting arc gauges, and sweeping radar calipers snap between mechanical detents around an open pitch-black center logo safe zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.6 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aHigh = shapeAudio(uAudioHigh);
    
    for (int i = 0; i < 7; i++) {
        if (float(i) >= uRingCount) continue;
        float fi = float(i);
        float targetR = 0.48 + fi * 0.08;
        float ringDist = abs(r - targetR);
        
        float ticks = step(0.85, abs(sin(theta * uTickDensity + t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0))));
        float arc = smoothstep(0.01, 0.0, ringDist);
        
        vec3 ringCol = mix(vec3(0.2, 0.9, 1.0), vec3(0.9, 0.4, 1.0), fi / 6.0);
        col += arc * ticks * ringCol * uGlow * (1.0 + 2.0 * aLow);
    }
    
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
