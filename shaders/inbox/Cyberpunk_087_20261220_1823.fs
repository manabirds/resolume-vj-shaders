/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x); // Mirror Symmetry
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float depth = 1.0 / (length(uv) + 0.05);
    float angle = atan(uv.y, uv.x);
    
    for (int i = 0; i < 8; i++) {
        float z = float(i) / 8.0;
        float zPos = fract(z - loopProgress);
        float scale = zPos * 3.0 + 0.05;
        vec2 p = uv / scale;
        
        float rot = sin(t + zPos * 3.14) * 0.2;
        mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
        p = m * p;
        
        float d = abs(sdHexagon(p, 0.4)) - 0.015;
        float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853 + zPos * 4.0), 3.0) * (1.0 + audioBass);
        float glow = glowIntensity / (abs(d) * 60.0 + 0.1) * zPos * pulse;
        
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, fract(zPos + hueShift));
        col += gateCol * glow;
    }
    
    col = smoothstep(0.02, 0.95, col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
