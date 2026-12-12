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
      "DEFAULT": 0.33,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gearCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "coreSize",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "coreColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 1.0, 0.4, 1.0]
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
    
    float loopProgress = mod(TIME * speed * 0.2, 1.0);
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gearAngle = a + t;
    float gear = sin(gearAngle * gearCount);
    gear = smoothstep(0.2, 0.5, abs(gear));
    
    float ringDist = abs(r - coreSize);
    float ring = smoothstep(0.08, 0.0, ringDist);
    
    float coreDist = r;
    float core = smoothstep(coreSize * 0.6, 0.0, coreDist);
    
    float pulse = 0.8 + 0.2 * sin(t * 2.0) + audioMed * 0.5;
    
    vec3 col = coreColor.rgb * core * 2.0;
    col += hsv2rgb(vec3(hueShift + r * 0.5, 0.9, 1.0)) * ring * pulse;
    col += vec3(0.2, 0.8, 1.0) * (1.0 - gear) * smoothstep(coreSize * 1.2, coreSize * 0.5, r);
    
    col *= glowIntensity;
    col *= smoothstep(0.9, 0.2, r);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
