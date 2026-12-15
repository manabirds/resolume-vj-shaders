/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "popDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * vec2(p.x + p.y, p.x + p.y), p - 0.5 * vec2(p.x + p.y, p.x + p.y)))) * sign(p.x - p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    vec2 hUv = uv * 2.5;
    hUv.y -= sin(ang + hUv.x) * 0.2;
    float d = sdHeart(hUv + vec2(0.0, 0.2));
    
    float fill = smoothstep(0.02, 0.0, d);
    float rim = smoothstep(0.05, 0.0, abs(d)) * 0.8;
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0) * audioBass;
    vec3 heartCol = mix(vec3(1.0, 0.2, 0.6), vec3(1.0, 0.6, 0.1), sin(ang + hueShift * 6.28) * 0.5 + 0.5);
    vec3 col = (heartCol * fill + vec3(1.0) * rim) * (1.0 + beat * 0.4);
    
    float sparkles = pow(clamp(sin(uv.x * 20.0 + ang) * cos(uv.y * 20.0 - ang), 0.0, 1.0), 10.0);
    col += vec3(1.0, 0.9, 0.4) * sparkles * 2.0;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
