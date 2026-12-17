/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Geometric"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "rotationSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
  ],
  "CREDIT": "Resolume Arena Expert"
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float cAngle = cos(t * rotationSpeed);
    float sAngle = sin(t * rotationSpeed);
    mat2 rot = mat2(cAngle, -sAngle, sAngle, cAngle);
    uv *= rot;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscope symmetry
    float segments = 6.0;
    a = mod(a, 6.2831853 / segments);
    a = abs(a - 3.14159265 / segments);
    
    vec2 st = vec2(cos(a), sin(a)) * r * scale;
    
    float tLoop = sin(t);
    float pattern = sin(st.x * 3.14159 + tLoop) * cos(st.y * 3.14159 - tLoop);
    pattern += audioBass * 0.4;
    
    float lineShape = abs(pattern) / (0.02 + 0.05 * abs(r - 0.3));
    float outerRing = smoothstep(0.01, 0.0, abs(r - (0.4 + 0.1 * sin(t)))-0.01);
    
    float intensity = (1.0 / (lineShape + 0.1)) + outerRing * 2.0;
    intensity *= glowIntensity * (1.0 + audioHigh * 0.5);
    
    vec3 baseCol = primaryColor.rgb;
    vec3 col = baseCol * intensity;
    col = mix(col, hsv2rgb(vec3(hueShift + r * 0.5 + t * 0.1, 0.8, 1.0)), 0.3);
    
    col *= smoothstep(0.8, 0.2, r);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
