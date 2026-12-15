/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float rot = loopT * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + rot;
    
    float N = floor(complexity);
    float sector = 6.2831853 / N;
    a = mod(a, sector) - sector * 0.5;
    
    vec2 p = r * vec2(cos(a), sin(a));
    float ring1 = abs(sin(r * 20.0 - rot * 2.0));
    float line1 = abs(p.y) - 0.002;
    float line2 = abs(length(p - vec2(0.3, 0.0)) - 0.15);
    
    float d = min(line1, line2);
    float light = 0.003 / (abs(d) + 0.001);
    light *= smoothstep(0.8, 0.1, r);
    
    float pulse = 1.0 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), sin(r * 10.0 + hueShift * 6.28) * 0.5 + 0.5);
    col *= light * glow * pulse;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
