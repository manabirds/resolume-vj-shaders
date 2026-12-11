/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float st = sin(t), ct = cos(t);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = abs(sin(a * gearDensity + t * 2.0)) * 0.08 + coreSize;
    float gear2 = abs(cos(a * (gearDensity * 0.5) - t * 3.0)) * 0.05 + (coreSize * 0.7);
    
    vec2 uvRot = rot(t * 0.5) * uv;
    float turbine = step(0.5, abs(sin(atan(uvRot.y, uvRot.x) * 8.0 + t * 4.0)));
    
    float coreMask = smoothstep(coreSize + 0.05, coreSize, r);
    float ring1 = smoothstep(0.01, 0.0, abs(r - gear1));
    float ring2 = smoothstep(0.01, 0.0, abs(r - gear2));
    
    vec3 col = vec3(0.0);
    
    vec3 baseTint = coreColor.rgb;
    vec3 altTint = vec3(1.0 - baseTint.r, 1.0 - baseTint.g, 1.0 - baseTint.b);
    
    col += baseTint * ring1 * 2.0;
    col += altTint * ring2 * 1.5;
    col += baseTint * coreMask * (1.5 + audioBass * 1.5);
    col += vec3(0.8, 0.9, 1.0) * turbine * smoothstep(coreSize + 0.2, coreSize, r) * smoothstep(0.3, 0.2, r);
    
    float reticle = smoothstep(0.005, 0.0, abs(r - 0.75)) * step(0.0, sin(a * 4.0 + t));
    col += altTint * reticle * 1.2;
    
    col *= glow;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
