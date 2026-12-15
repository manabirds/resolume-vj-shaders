/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "scanlineDensity",
      "TYPE": "float",
      "DEFAULT": 40.0,
      "MIN": 10.0,
      "MAX": 100.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    }
  ]
}*/
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0);
    
    float slice = floor(uv.y * scanlineDensity) / scanlineDensity;
    float shift = (random(vec2(slice, floor(t * 10.0))) - 0.5) * 0.1 * glitchIntensity;
    
    vec2 uvR = uv + vec2(shift + 0.005 * glitchIntensity, 0.0);
    vec2 uvG = uv + vec2(shift, 0.0);
    vec2 uvB = uv + vec2(shift - 0.005 * glitchIntensity, 0.0);
    
    float streamR = step(0.85, random(vec2(floor(uvR.x * 30.0), floor(uvR.y * 20.0 - t * 5.0))));
    float streamG = step(0.85, random(vec2(floor(uvG.x * 30.0), floor(uvG.y * 20.0 - t * 5.0))));
    float streamB = step(0.85, random(vec2(floor(uvB.x * 30.0), floor(uvB.y * 20.0 - t * 5.0))));
    
    vec3 col = vec3(streamR, streamG, streamB);
    col *= (1.0 + audioHigh * 1.5);
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
