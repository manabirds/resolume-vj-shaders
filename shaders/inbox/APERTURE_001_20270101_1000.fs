/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking curved shutter blades overlap with crisp machined specular edges around a pitch-black circular safe zone, snapping open and closed with taut mechanical recoil along precision perimeter f-stop index markings.",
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
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uBlades",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uOpenAmount",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.35,
      "MAX": 0.9
    },
    {
      "NAME": "uTickDensity",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 12.0,
      "MAX": 48.0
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  if (r < 0.35) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float sector = mod(theta * uBlades / 3.14159265 + t, 1.0);
  float bladeEdge = abs(sector - 0.5);

  float d = abs(r - (uOpenAmount + 0.1 * sin(t + audioKick)));
  float line = smoothstep(0.04, 0.0, d) * smoothstep(0.1, 0.3, bladeEdge);

  vec3 col = vec3(0.1, 0.7, 1.0) * line * uGlow;
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  if (luma < 0.02) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
