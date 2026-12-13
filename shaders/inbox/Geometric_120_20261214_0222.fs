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
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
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
      "DEFAULT": [0.8, 0.2, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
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
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioHigh * 0.5;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float angleSeg = 6.2831853 / complexity;
    a = mod(a, angleSeg) - angleSeg * 0.5;
    vec2 st = vec2(cos(a), sin(a)) * r;
    
    float tunnel = fract(1.0 / (r + 0.02) + t);
    float pattern = smoothstep(0.4, 0.45, abs(sin(st.x * 10.0 + t) * cos(st.y * 10.0 - t)));
    
    vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, sin(tunnel * 3.1415 + t) * 0.5 + 0.5);
    float intensity = pattern * smoothstep(1.2, 0.1, r) * (1.0 + tunnel * 2.0);
    
    vec3 finalCol = col * intensity * (1.5 + beat * 1.0) * glowIntensity;
    finalCol = hueShiftColor(finalCol, hueShift);
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}
