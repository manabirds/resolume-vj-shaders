/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Inclined orbital rings and precision compass degree markings hover at three-quarter pitch over empty black space, precessing smoothly around sharp luminous cardinal pointers.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    // Tilted ellipse mapping
    vec2 tuv = uv;
    tuv.y /= max(0.2, 1.0 - uTilt * cos(t));
    float tr = length(tuv);
    
    float ring1 = smoothstep(0.01, 0.0, abs(tr - 0.45) - 0.005);
    float ring2 = smoothstep(0.01, 0.0, abs(tr - 0.65) - 0.004);
    
    float ticks = step(0.85, cos(theta * uTicks)) * smoothstep(0.4, 0.43, tr) * smoothstep(0.67, 0.64, tr);
    
    float crosshair = smoothstep(0.005, 0.0, abs(uv.x)) * step(abs(uv.y), 0.7) + 
                      smoothstep(0.005, 0.0, abs(uv.y)) * step(abs(uv.x), 0.7);
    
    float audioMidShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float intensity = (ring1 * 1.5 + ring2 * 1.2 + ticks * 2.0 + crosshair * 0.8);
    intensity *= (1.0 + audioMidShaped * 2.5);
    
    vec3 col = vec3(0.9, 0.7, 0.2) * ring1 + 
               vec3(0.0, 0.8, 1.0) * ring2 + 
               vec3(1.0, 1.0, 1.0) * (ticks + crosshair);
    
    col *= intensity;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
