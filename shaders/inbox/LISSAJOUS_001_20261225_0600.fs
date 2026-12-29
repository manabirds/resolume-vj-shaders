/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with multi-phase afterglow trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.15, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    const int SEGMENTS = 48;
    float minDist = 10.0;
    float closestProgress = 0.0;
    
    for (int i = 0; i < SEGMENTS; i++) {
        float s = float(i) / float(SEGMENTS);
        float curveT = s * 6.2831853 + t;
        float x = sin(uFreqA * curveT + 0.5) * 0.45;
        float y = sin(uFreqB * curveT) * 0.45;
        vec2 pt = vec2(x, y);
        
        float d = length(uv - pt);
        if (d < minDist) {
            minDist = d;
            closestProgress = s;
        }
    }
    
    float glow = uGlow / (minDist + 0.002);
    glow *= (1.0 + audioBoost * 2.5);
    
    vec3 curveColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.5, 1.0, 0.7), closestProgress);
    if (glow > 2.0) curveColor = vec3(1.0);
    
    col = curveColor * glow;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
