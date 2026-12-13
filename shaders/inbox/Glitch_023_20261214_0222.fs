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
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "sliceDensity",
      "TYPE": "float",
      "DEFAULT": 15.0,
      "MIN": 2.0,
      "MAX": 40.0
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
      "DEFAULT": [0.0, 1.0, 0.6, 1.0]
    }
  ]
}*/
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

vec3 hueShiftColor(vec3 col, float shift) {
    vec3 p = vec3(0.57735, 0.57735, 0.57735);
    float cosA = cos(shift * 6.2831853);
    float sinA = sin(shift * 6.2831853);
    return col * cosA + cross(p, col) * sinA + p * dot(p, col) * (1.0 - cosA);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioMed * 0.5;
    
    float slice = floor(uv.y * sliceDensity + t * 5.0);
    float offset = (random(vec2(slice, floor(t))) - 0.5) * 0.2 * glitchIntensity * (1.0 + beat);
    
    vec2 uvR = uv + vec2(offset + 0.02, 0.0);
    vec2 uvG = uv + vec2(offset, 0.0);
    vec2 uvB = uv + vec2(offset - 0.02, 0.0);
    
    float lineR = smoothstep(0.48, 0.5, abs(fract(uvR.x * 5.0 + t * 2.0) - 0.5));
    float lineG = smoothstep(0.48, 0.5, abs(fract(uvG.x * 5.0 + t * 2.0) - 0.5));
    float lineB = smoothstep(0.48, 0.5, abs(fract(uvB.x * 5.0 + t * 2.0) - 0.5));
    
    vec3 col = vec3(lineR, lineG, lineB) * primaryColor.rgb;
    float scanline = sin(uv.y * RENDERSIZE.y * 0.5) * 0.15 + 0.85;
    
    col *= scanline * glowIntensity * (1.0 + beat * 0.5);
    col = hueShiftColor(col, hueShift);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
