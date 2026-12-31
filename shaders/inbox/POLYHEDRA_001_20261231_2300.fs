/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An outer icosahedron and counter-rotating inner octahedron project pure glowing vector edges in space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uRotSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * uRotSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    float poly1 = abs(sin(angle * 5.0 + t)) * 0.4 + 0.2;
    float poly2 = abs(cos(angle * 4.0 - t * 1.5)) * 0.3 + 0.3;
    
    float edge1 = smoothstep(uLineWidth, 0.0, abs(r - poly1));
    float edge2 = smoothstep(uLineWidth, 0.0, abs(r - poly2));
    
    vec3 col = vec3(0.0);
    col += vec3(0.2, 0.9, 1.0) * edge1 * uGlow * (1.0 + bass);
    col += vec3(1.0, 0.3, 0.8) * edge2 * uGlow * (1.0 + bass * uVertexFlare);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
