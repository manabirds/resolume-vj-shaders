/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested epitrochoid and hypotrochoid spirograph curves trace iridescent geometric halos around a protected center logo zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bass = shapedFft(0.5, TIME, 1.0) * uAudioGain;
    
    float R = 0.35 + 0.05 * sin(t);
    float r_inner = 0.15 + 0.03 * cos(t * 1.5);
    float d = 0.0;
    
    for (int i = 0; i < 16; i++) {
        float theta = float(i) * 0.392699 + t;
        float R_k = R * (1.0 + 0.1 * sin(float(i) + t));
        vec2 pt = vec2(
            (R_k - r_inner) * cos(theta) + r_inner * cos(uHarmonicRatio * theta),
            (R_k - r_inner) * sin(theta) - r_inner * sin(uHarmonicRatio * theta)
        );
        d += 0.003 / (abs(length(uv - pt) - 0.02) + 0.002);
    }
    
    vec3 col = vec3(0.1, 0.6, 1.0) * d * uGlow;
    col += vec3(0.9, 0.2, 0.8) * d * 0.5 * (1.0 + bass);
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= safeMask;
    
    col = acesApprox(col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = layer3Alpha(col, 0.02, 0.08) * safeMask;
    
    gl_FragColor = vec4(col, alpha);
}
