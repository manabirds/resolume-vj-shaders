/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex armillary astrolabe rings tilt along multiple axes, featuring precise degree markings and orbital pulse annotations.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    if (r >= uCenterGap) {
        float ring1 = abs(r - 0.55);
        float ring2 = abs(r - 0.75);
        
        float ticks1 = smoothstep(0.01, 0.0, abs(fract(theta * 24.0 + t) - 0.5)) * step(ring1, 0.02);
        float ticks2 = smoothstep(0.01, 0.0, abs(fract(theta * 36.0 - t * 1.5) - 0.5)) * step(ring2, 0.02);
        
        float r1 = smoothstep(0.008, 0.0, ring1);
        float r2 = smoothstep(0.008, 0.0, ring2);
        
        col += vec3(0.2, 0.9, 1.0) * (r1 + ticks1) * uGlow;
        col += vec3(1.0, 0.6, 0.2) * (r2 + ticks2) * uGlow;
    }
    
    col = col * uExposure;
    col = col / (col + vec3(1.0));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
