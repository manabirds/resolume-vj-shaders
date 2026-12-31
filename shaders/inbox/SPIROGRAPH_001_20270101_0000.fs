/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous multi-lobed epitrochoid curves weave intricate geometric lace patterns around the outer border while leaving the center dark.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioVal = 0.22 + 0.14 * sin(TIME * 2.0); 
    float shapeA = pow(clamp(audioVal, 0.0, 1.0), 2.5) * uAudioGain;
    
    float R = 0.4 * uScale;
    float r_epi = 0.15 * (1.0 + shapeA);
    float d = 0.25;
    
    float accum = 0.0;
    for(int i=0; i<4; i++) {
        float phi = t + float(i) * 1.57079;
        float x = (R + r_epi) * cos(phi) - d * cos((R + r_epi) * phi / r_epi);
        float y = (R + r_epi) * sin(phi) - d * sin((R + r_epi) * phi / r_epi);
        vec2 center = vec2(x, y);
        float dist = abs(length(uv - center) - 0.18);
        accum += smoothstep(0.04, 0.0, dist);
    }
    
    float ring = abs(r - (0.35 + 0.1 * sin(theta * uHarmonicRatio + t)));
    float lace = smoothstep(0.015, 0.0, ring) * accum;
    
    vec3 col = vec3(0.1, 0.7, 1.0) * lace * uGlow;
    col += vec3(0.8, 0.2, 0.9) * accum * 0.5;
    
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
