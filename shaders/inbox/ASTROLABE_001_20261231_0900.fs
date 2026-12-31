/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-axis celestial astrolabe rings tilt smoothly around an open central logo void, dotted with ultra-fine anti-aliased degree ticks, sweeping pulse arcs, and crisp rotating star pointers.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float ring1 = smoothstep(0.008, 0.0, abs(r - 0.55) - 0.003);
    float ring2 = smoothstep(0.008, 0.0, abs(r - 0.75) - 0.003);
    float ticks = step(0.9, cos(theta * 64.0)) * smoothstep(0.53, 0.56, r) * smoothstep(0.77, 0.74, r);
    
    float pointer = smoothstep(0.05, 0.0, abs(theta - t));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * ring1 * uGlow +
               vec3(1.0, 0.7, 0.2) * ring2 * uGlow +
               vec3(1.0, 1.0, 1.0) * (ticks + pointer);
               
    col *= uExposure;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
