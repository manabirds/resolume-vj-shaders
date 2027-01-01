/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum bars rise and fall dynamically against a pitch-black background, leaving open space above.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float symX = abs(uv.x);
  float barId = floor(symX * uBarCount);
  float barColCoord = fract(symX * uBarCount);
  
  float lowMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float midMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float highMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float audioFactor = mix(lowMod, highMod, barId / uBarCount);
  float height = 0.2 + 0.5 * abs(sin(barId * 0.5 + t)) + audioFactor * 0.6;
  
  float yPos = uv.y + 0.4;
  float segCoord = yPos * uSegments;
  float segId = floor(segCoord);
  float segCell = fract(segCoord);
  
  vec3 col = vec3(0.0);
  if (yPos >= 0.0 && yPos < height && barColCoord > 0.15 && barColCoord < 0.85 && segCell > 0.15) {
    if (segId / uSegments > height - 0.08) {
      col = vec3(1.0, 0.2, 0.8);
    } else {
      col = vec3(0.1, 0.7, 1.0) * (0.5 + 0.5 * (segId / uSegments));
    }
  }
  
  col *= smoothstep(1.15, 0.75, symX);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
