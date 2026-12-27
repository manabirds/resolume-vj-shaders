/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe ring system featuring fine anti-aliased degree ticks and orbital pulse arcs rotates around a secure pitch-black center logo zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        float ringR = 0.5 + fi * 0.08;
        float d = abs(r - ringR);
        float aa = max(fwidth(d), 1e-4);
        float ring = smoothstep(0.01 + aa, 0.0, d);
        
        float ticks = step(0.85, abs(sin(theta * (12.0 + fi * 6.0) + t * (fi + 1.0))));
        vec3 ringCol = mix(vec3(1.0, 0.8, 0.3), vec3(0.0, 0.8, 1.0), fi / 5.0);
        col += ringCol * (ring + ticks * 0.5) * uGlow;
    }
    
    if (r < uCenterGap) {
        col = vec3(0.0);
    }
    
    col = acesApprox(col * uExposure);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
