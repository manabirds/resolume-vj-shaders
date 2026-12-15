/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }
  ]
}*/
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    float sliceIdx = floor(uv.y * sliceDensity);
    float sliceNoise = random(vec2(sliceIdx, floor(ang * 5.0)));
    
    vec2 offset = vec2(0.0);
    if (sliceNoise > 0.6) {
        offset.x = (sliceNoise - 0.5) * 0.3 * sin(ang * 2.0);
    }
    
    vec2 st = uv + offset;
    float line = smoothstep(0.02, 0.0, abs(sin(st.x * 20.0 + ang)));
    
    vec3 col;
    col.r = smoothstep(0.05, 0.0, abs(st.x + 0.02 * sin(ang) - 0.1));
    col.g = smoothstep(0.05, 0.0, abs(st.x - 0.1));
    col.b = smoothstep(0.05, 0.0, abs(st.x - 0.02 * sin(ang) - 0.1));
    
    col *= (1.0 + audioHigh * 2.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
