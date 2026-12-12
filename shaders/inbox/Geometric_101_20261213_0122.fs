/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.8, 1.0, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float loopProgress = mod(TIME * speed * 0.25, 1.0);
    float t = loopProgress * 6.2831853;
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    
    float z = 1.0 / (radius + 0.05) + cos(t) * 1.5;
    float a = angle * complexity + sin(z + t);
    
    float pat = sin(a) * cos(z * 2.0 - t);
    pat = smoothstep(0.2, 0.9, abs(pat));
    
    float audioBoost = 1.0 + audioBass * 0.5;
    
    vec3 baseCol = primaryColor.rgb;
    float hue = fract(hueShift + radius * 0.2 + loopProgress);
    vec3 col = mix(baseCol, hsv2rgb(vec3(hue, 0.8, 1.0)), 0.5);
    
    col *= pat * glowIntensity * audioBoost;
    col *= smoothstep(1.5, 0.1, radius);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
