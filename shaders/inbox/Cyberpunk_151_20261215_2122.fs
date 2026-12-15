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
      "NAME": "tunnelDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.1, 0.6, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0;
    float zOffset = t * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioBoost = 1.0 + audioBass * 0.5;
    
    for (float i = 0.0; i < 6.0; i++) {
        float z = mod(i * 0.8 - zOffset, 4.8);
        float scale = 1.0 / (z + 0.2);
        vec2 p = uv * scale;
        
        float d = abs(sdHexagon(p, 0.8)) - 0.03;
        float intensity = smoothstep(0.05, 0.0, d) * scale * scale * 1.5;
        
        float colMix = fract(i * 0.2 + hueShift + t);
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, colMix);
        
        col += gateCol * intensity * audioBoost;
    }
    
    col *= glowIntensity;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
