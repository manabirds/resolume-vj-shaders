/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested epitrochoid and hypotrochoid gear-curves sweep crisp iridescent petal cusps around an untouched dark central medallion as shifting gear-ratio precession unfolds new orbital lobes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    float bass = shapeAudio(audioBass) * uAudioGain;
    
    float petals = uHarmonicRatio;
    float wave = sin(th * petals + t * 2.0) * 0.15;
    float orbitR = 0.55 + wave + bass * 0.05;
    
    float d = abs(r - orbitR);
    float line = smoothstep(0.015, 0.0, d);
    
    vec3 col = vec3(0.0);
    vec3 spec = 0.5 + 0.5 * cos(th * 3.0 + t + vec3(0.0, 2.0, 4.0));
    col += spec * line * uGlow;
    
    float aperture = smoothstep(uCenterGap - 0.04, uCenterGap, r);
    col *= aperture;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
