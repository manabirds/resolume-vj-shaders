/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Aggressive horizontal slice displacements rip neon cyber data ribbons edge-to-edge across the entire frame, exploding crisp RGB chromatic splits and jagged strobe macroblocks on syncopated bursts.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    }
  ]
}*/
float hash12(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * .1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0);
    
    float slice = floor(uv.y * uScale + t);
    float shift = (hash12(vec2(slice, floor(t))) - 0.5) * 0.2;
    
    vec2 uvR = uv + vec2(shift + 0.01, 0.0);
    vec2 uvG = uv + vec2(shift, 0.0);
    vec2 uvB = uv + vec2(shift - 0.01, 0.0);
    
    float patR = sin(uvR.x * 20.0 + t * 5.5 + slice);
    float patG = cos(uvG.y * 20.0 - t * 4.2 + slice);
    float patB = sin((uvB.x + uvB.y) * 15.0 + t * 6.1);
    
    vec3 col = vec3(patR, patG, patB) * uGlow;
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}
