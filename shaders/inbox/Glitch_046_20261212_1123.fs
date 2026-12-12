/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glitchColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] }
  ]
}*/
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    float slice = floor(uv.y * sliceDensity);
    float rnd = random(vec2(slice, floor(t * 4.0)));
    
    float shift = (rnd - 0.5) * splitAmount * step(0.6, rnd);
    vec2 p = uv + vec2(shift, 0.0);
    
    float stream = fract(p.x * 10.0 + p.y * 2.0 + t * streamSpeed);
    float block = step(0.8, stream) * step(0.3, rnd);
    
    vec3 col = glitchColor.rgb * block;
    col.r += step(0.9, stream) * 0.5;
    col *= (1.0 + audioBass * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
