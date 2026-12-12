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
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "itemScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y > 0.0) ? 1.0 : -1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= itemScale;
    
    float loopProgress = mod(TIME * speed * 0.15, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv;
    p.y += sin(t) * 0.1;
    p.x += cos(t * 0.5) * 0.1;
    
    float d = sdHeart(p * 2.5);
    float heartShape = smoothstep(0.05, -0.05, d);
    
    vec3 colBase = primaryColor.rgb;
    vec3 col = mix(colBase, hsv2rgb(vec3(hueShift + uv.x * 0.2, 0.7, 1.0)), 0.5);
    
    float specular = smoothstep(0.4, 0.0, length(p - vec2(-0.2, 0.3)));
    
    vec3 finalCol = col * heartShape * (1.0 + audioHigh * 0.8);
    finalCol += vec3(1.0) * specular * heartShape * 0.8;
    finalCol += hsv2rgb(vec3(uv.y * 0.5 + t * 0.1, 0.5, 0.3)) * (1.0 - heartShape) * 0.5;
    
    finalCol *= glowIntensity;
    
    gl_FragColor = vec4(finalCol, 1.0);
}
