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
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.2,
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
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.0, 0.5, 1.0]
    }
  ]
}*/
vec3 hueShiftColor(vec3 col, float shift) {
    vec3 p = vec3(0.57735, 0.57735, 0.57735);
    float cosA = cos(shift * 6.2831853);
    float sinA = sin(shift * 6.2831853);
    return col * cosA + cross(p, col) * sinA + p * dot(p, col) * (1.0 - cosA);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.5;
    
    vec2 p = uv * zoom;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float tunnel = fract(1.0 / (r + 0.05) - t * 0.5);
    float gate = smoothstep(0.4, 0.45, abs(fract(a * 4.0 + t) - 0.5));
    
    float mask = smoothstep(1.5, 0.2, r);
    
    vec3 col1 = primaryColor.rgb;
    vec3 col2 = secondaryColor.rgb;
    
    vec3 finalCol = mix(col1, col2, sin(tunnel * 3.1415 + t) * 0.5 + 0.5);
    float pattern = smoothstep(0.1, 0.02, abs(tunnel - 0.5)) * gate * mask;
    
    finalCol *= pattern * (2.0 + beat * 1.5) * glowIntensity;
    finalCol = hueShiftColor(finalCol, hueShift);
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}
