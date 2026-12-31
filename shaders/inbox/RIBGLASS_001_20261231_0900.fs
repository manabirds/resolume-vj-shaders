/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Parallel vertical fluted glass columns bend iridescent liquid light waves across repeating cylindrical lenses, producing full-frame chromatic sheen bands separated by crisp dark rib creases.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float aspect = RENDERSIZE.x / RENDERSIZE.y;
  vec2 p = uv;
  p.x *= aspect;
  
  float xCoord = fract(p.x * uRibs);
  float normalX = (xCoord - 0.5) * 2.0;
  float lensDist = sqrt(clamp(1.0 - normalX * normalX, 0.0, 1.0));
  
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float refrOffset = normalX * uRefraction * (1.0 + audioMod * 0.5);
  
  float flowCoord = p.y + sin(t + p.x * 2.0) * 0.1 + refrOffset;
  float specPhase = flowCoord * uIridescence + t;
  
  vec3 col = vec3(
    sin(specPhase) * 0.5 + 0.5,
    sin(specPhase + 2.094) * 0.5 + 0.5,
    sin(specPhase + 4.188) * 0.5 + 0.5
  );
  
  float crease = smoothstep(0.42, 0.49, abs(xCoord - 0.5));
  col *= (1.0 - crease * 0.7);
  
  gl_FragColor = vec4(col, 1.0);
}
