/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-indexing chronograph arcs studded with razor sub-degree tick marks and chamfered locking lugs rotate cleanly outside a guaranteed dark circular aperture sized by the center gap control." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed * uDirection, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    if (r > uCenterGap) {
        for (int i = 0; i < 8; i++) {
            if (float(i) >= uRingCount) continue;
            float fi = float(i);
            float ringR = uCenterGap + 0.06 * (fi + 1.0);
            float dRing = abs(r - ringR);
            float ringAlpha = smoothstep(0.005, 0.001, dRing);
            
            float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
            float segTh = th + dir * t * (1.0 + 0.1 * fi) + audioHigh * 0.2;
            float ticks = abs(sin(segTh * uTickDensity));
            float tickMask = smoothstep(0.2, 0.05, ticks);
            
            vec3 ringCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.9, 0.3, 0.9), fi / uRingCount);
            col += ringAlpha * tickMask * ringCol * uGlow * (1.0 + audioLow);
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
