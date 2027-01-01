/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-rotating epitrochoid and hypotrochoid hairline loops weave a luminous outer filigree halo shimmering with thin-film optical interference around an untouched pitch-black center logo zone.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    
    float R = 0.35;
    float r_epi = 0.12;
    float d = 0.22;
    float phi = t * uHarmonicRatio;
    
    float curveD = 10.0;
    for(int i=0; i<4; i++) {
        float ft = t + float(i) * 1.5707;
        vec2 pt = vec2(
            (R + r_epi) * cos(ft) - d * cos((R + r_epi) * ft / r_epi),
            (R + r_epi) * sin(ft) - d * sin((R + r_epi) * ft / r_epi)
        );
        curveD = min(curveD, length(uv - pt));
    }
    
    float lineAcc = smoothstep(0.015, 0.0, curveD) * uGlow;
    vec3 col = thinFilmSpectrum(curveD * 8.0 + t) * lineAcc * (1.0 + audioBass * uAudioGain);
    
    col *= safeMask;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
