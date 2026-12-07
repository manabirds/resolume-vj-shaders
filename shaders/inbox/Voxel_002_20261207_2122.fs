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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 30.0
    },
    {
      "NAME": "elevation",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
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
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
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
  
  float t = TIME * speed + phase * 6.2831853;
  
  // Iso projection coordinates
  vec2 p = uv * scale;
  p.y += t * 0.5;
  
  // Hexagonal grid approximation for isometric cubes
  vec2 st = p;
  st.x *= 1.1547;
  
  vec2 id = floor(st);
  vec2 f = fract(st);
  
  // Wave height based on position and time
  float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * elevation;
  wave += audioBass * 0.8;
  
  // Cube shading pseudo-3D
  float distToCenter = length(f - 0.5);
  float heightFactor = smoothstep(0.0, 1.0, wave + 0.5);
  
  // Edges glow
  float edge = smoothstep(0.4, 0.45, abs(f.x - 0.5)) + smoothstep(0.4, 0.45, abs(f.y - 0.5));
  
  vec3 col = vec3(0.0);
  vec3 baseCol = primaryColor.rgb;
  
  vec3 shiftedCol = hsv2rgb(vec3(hueShift + id.x * 0.02 + id.y * 0.03, 0.8, 1.0));
  vec3 finalTint = mix(baseCol, shiftedCol, 0.5);
  
  float light = (1.0 - edge) * (0.5 + heightFactor * 0.5);
  light += audioMed * 0.5;
  
  col = finalTint * light * glow;
  
  // Background fade
  col += vec3(0.02, 0.03, 0.05);
  
  gl_FragColor = vec4(col, 1.0);
}